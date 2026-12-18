using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public static class ApiClientService
    {
        public static Uri ApiBaseAddress { get; } = new("https://localhost:7298/api/");

        private static readonly HttpClient _client = new(new SessionBearerTokenHandler())
        {
            BaseAddress = ApiBaseAddress
        };

        public static HttpClient GetAuthenticatedClient()
        {
            if (!SessionManager.IsAuthenticated)
            {
                throw new InvalidOperationException("Bạn cần đăng nhập trước khi gọi API.");
            }

            return _client;
        }

        public static async Task<T?> GetFromJsonAsync<T>(string requestUri)
        {
            using var response = await GetAuthenticatedClient().GetAsync(requestUri);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public static async Task ShowApiResponseErrorAsync(string operation, string resourceName, HttpResponseMessage response)
        {
            if (ShowAuthorizationError(response.StatusCode))
            {
                return;
            }

            string details = await response.Content.ReadAsStringAsync();
            string message;
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                string validationErrors = ReadValidationErrors(details);
                message = string.IsNullOrWhiteSpace(validationErrors)
                    ? $"Dữ liệu {resourceName} không hợp lệ (HTTP 400). {details}"
                    : $"Dữ liệu {resourceName} không hợp lệ:\n{validationErrors}";
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                message = $"Không tìm thấy {resourceName} cần thao tác (HTTP 404). {details}";
            }
            else
            {
                message = $"{operation} (HTTP {(int)response.StatusCode}): {details}";
            }

            MessageBox.Show(message, "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static string ReadValidationErrors(string responseBody)
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(responseBody);
                if (!document.RootElement.TryGetProperty("errors", out JsonElement errors)
                    || errors.ValueKind != JsonValueKind.Object)
                {
                    return string.Empty;
                }

                return string.Join(
                    Environment.NewLine,
                    errors.EnumerateObject()
                        .SelectMany(property => property.Value.EnumerateArray()
                            .Where(value => value.ValueKind == JsonValueKind.String)
                            .Select(value => value.GetString()))
                        .Where(message => !string.IsNullOrWhiteSpace(message)));
            }
            catch (JsonException)
            {
                return string.Empty;
            }
        }

        public static bool ShowAuthorizationError(HttpStatusCode statusCode)
        {
            if (statusCode == HttpStatusCode.Unauthorized)
            {
                MessageBox.Show(
                    "Phiên đăng nhập không hợp lệ hoặc đã hết hạn. Vui lòng đăng nhập lại.",
                    "Yêu cầu đăng nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return true;
            }

            if (statusCode == HttpStatusCode.Forbidden)
            {
                MessageBox.Show(
                    "Tài khoản hiện tại không có quyền thực hiện thao tác này.",
                    "Không đủ quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return true;
            }

            return false;
        }

        public static void ShowRequestError(HttpRequestException exception, string resourceName)
        {
            if (exception.StatusCode is HttpStatusCode statusCode)
            {
                if (ShowAuthorizationError(statusCode))
                {
                    return;
                }

                string message = statusCode switch
                {
                    HttpStatusCode.BadRequest => $"Dữ liệu gửi đến API {resourceName} không hợp lệ (HTTP 400). {exception.Message}",
                    HttpStatusCode.NotFound => $"Không tìm thấy dữ liệu {resourceName} trên API (HTTP 404). {exception.Message}",
                    _ => $"API {resourceName} trả về lỗi HTTP {(int)statusCode}. {exception.Message}"
                };
                MessageBox.Show(message, "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                $"Không thể kết nối đến API {resourceName} tại {ApiBaseAddress}. Hãy kiểm tra API đang chạy.\n\n{exception.Message}",
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        public static void ShowTimeoutError(string resourceName, TaskCanceledException exception)
        {
            MessageBox.Show(
                $"Kết nối đến API {resourceName} bị quá thời gian chờ. Hãy kiểm tra API tại {ApiBaseAddress} rồi thử lại.\n\n{exception.Message}",
                "Hết thời gian chờ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private sealed class SessionBearerTokenHandler : DelegatingHandler
        {
            public SessionBearerTokenHandler()
                : base(new HttpClientHandler())
            {
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                request.Headers.Authorization = SessionManager.GetAuthorizationHeader();
                return base.SendAsync(request, cancellationToken);
            }
        }
    }
}
