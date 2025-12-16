using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NpsExclusionApp.Api.Data;
using NpsExclusionApp.Api.Services;
using NpsExclusionApp.Shared.Models;

namespace NpsExclusionApp.Api.Functions
{
    public class UploadAttachmentFunction
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;
        private readonly SupabaseStorageService _storage;
        private readonly string _bucket;

        public UploadAttachmentFunction(IDbContextFactory<AppDbContext> dbFactory, SupabaseStorageService storage, IConfiguration config)
        {
            _dbFactory = dbFactory;
            _storage = storage;
            _bucket = config["SUPABASE_BUCKET"] ?? "attachments";
        }

        private class UploadRequest
        {
            public Guid ExclusionRequestId { get; set; }
            public string FileName { get; set; } = string.Empty;
            public string ContentBase64 { get; set; } = string.Empty;
            public string ContentType { get; set; } = "application/octet-stream";
            public string UploadedById { get; set; } = string.Empty;
        }

        [Function("UploadAttachment")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "requests/{id:guid}/attachments")] HttpRequestData req,
            Guid id)
        {
            var body = await new System.IO.StreamReader(req.Body, Encoding.UTF8).ReadToEndAsync();
            UploadRequest? payload;
            try
            {
                payload = JsonSerializer.Deserialize<UploadRequest>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                payload = null;
            }

            if (payload == null || payload.ExclusionRequestId == Guid.Empty || string.IsNullOrWhiteSpace(payload.ContentBase64) || string.IsNullOrWhiteSpace(payload.FileName))
            {
                var bad = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("Payload inválido. Envie ExclusionRequestId, FileName e ContentBase64.");
                return bad;
            }

            if (payload.ExclusionRequestId != id)
            {
                var mismatch = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await mismatch.WriteStringAsync("Id na rota e no payload divergem.");
                return mismatch;
            }

            // Cria contexto por invocação
            using var db = _dbFactory.CreateDbContext();

            var requestEntity = await db.ExclusionRequests.FirstOrDefaultAsync(r => r.Id == id);
            if (requestEntity == null)
            {
                var nf = req.CreateResponse(System.Net.HttpStatusCode.NotFound);
                await nf.WriteStringAsync("ExclusionRequest não encontrada.");
                return nf;
            }

            byte[] content;
            try
            {
                content = Convert.FromBase64String(payload.ContentBase64);
            }
            catch (FormatException)
            {
                var bad = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("ContentBase64 inválido.");
                return bad;
            }

            var safeFileName = System.IO.Path.GetFileName(payload.FileName);
            var path = $"{id}/{DateTime.UtcNow.Ticks}_{safeFileName}";

            var uploaded = await _storage.UploadAsync(_bucket, path, content, payload.ContentType);
            if (!uploaded)
            {
                var err = req.CreateResponse(System.Net.HttpStatusCode.InternalServerError);
                await err.WriteStringAsync("Falha no upload para storage.");
                return err;
            }

            var attachment = new Attachment
            {
                Id = Guid.NewGuid(),
                ExclusionRequestId = id,
                FileName = safeFileName,
                BlobPath = path,
                ContentType = payload.ContentType,
                Size = content.LongLength,
                UploadedById = payload.UploadedById ?? string.Empty,
                UploadedAt = DateTime.UtcNow
            };

            db.Attachments.Add(attachment);
            await db.SaveChangesAsync();

            var created = req.CreateResponse(System.Net.HttpStatusCode.Created);
            await created.WriteAsJsonAsync(attachment);
            return created;
        }
    }
}
