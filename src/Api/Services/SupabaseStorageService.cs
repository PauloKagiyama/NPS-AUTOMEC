using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace NpsExclusionApp.Api.Services
{
    public class SupabaseStorageService
    {
        private readonly HttpClient _http;
        private readonly string _supabaseUrl;
        private readonly string _serviceKey;

        public SupabaseStorageService(HttpClient http, string supabaseUrl, string serviceKey)
        {
            _http = http ?? throw new ArgumentNullException(nameof(http));
            _supabaseUrl = supabaseUrl?.TrimEnd('/') ?? throw new ArgumentNullException(nameof(supabaseUrl));
            _serviceKey = serviceKey ?? throw new ArgumentNullException(nameof(serviceKey));
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _serviceKey);
        }

        public async Task<bool> UploadAsync(string bucket, string path, byte[] content, string contentType)
        {
            if (string.IsNullOrWhiteSpace(bucket)) throw new ArgumentNullException(nameof(bucket));
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentNullException(nameof(path));
            if (content == null) throw new ArgumentNullException(nameof(content));

            var url = $"{_supabaseUrl}/storage/v1/object/{bucket}/{path}";

            using var contentStream = new ByteArrayContent(content);
            contentStream.Headers.ContentType = new MediaTypeHeaderValue(string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);
            contentStream.Headers.Add("x-upsert", "false");

            var resp = await _http.PutAsync(url, contentStream);
            return resp.IsSuccessStatusCode;
        }

        public async Task<string?> GetSignedUrlAsync(string bucket, string path, int expiresInSeconds = 60)
        {
            var url = $"{_supabaseUrl}/storage/v1/object/sign/{bucket}/{path}?expiresIn={expiresInSeconds}";
            using var resp = await _http.PostAsync(url, null);
            if (!resp.IsSuccessStatusCode) return null;
            var json = await resp.Content.ReadAsStringAsync();
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("signedURL", out var node))
                    return node.GetString();
            }
            catch
            {
            }

            return null;
        }
    }
}   
