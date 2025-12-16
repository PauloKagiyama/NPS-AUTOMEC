using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using NpsExclusionApp.Api.Data;
using NpsExclusionApp.Shared.Models;
using System.Text.Json;

namespace NpsExclusionApp.Api.Functions
{
    public class ExclusionRequestsFunction
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public ExclusionRequestsFunction(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        [Function("CreateRequest")]
        public async Task<HttpResponseData> CreateRequest([HttpTrigger(AuthorizationLevel.Function, "post", Route = "requests")] HttpRequestData req)
        {
            var body = await new System.IO.StreamReader(req.Body).ReadToEndAsync();
            var model = JsonSerializer.Deserialize<ExclusionRequest>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (model == null)
            {
                var bad = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("Invalid payload");
                return bad;
            }

            model.Id = Guid.NewGuid();
            model.CreatedAt = DateTime.UtcNow;

            using var db = _dbFactory.CreateDbContext();
            db.ExclusionRequests.Add(model);
            await db.SaveChangesAsync();

            var res = req.CreateResponse(System.Net.HttpStatusCode.Created);
            await res.WriteAsJsonAsync(model);
            return res;
        }

        [Function("GetRequest")]
        public async Task<HttpResponseData> GetRequest([HttpTrigger(AuthorizationLevel.Function, "get", Route = "requests/{id:guid}")] HttpRequestData req, Guid id)
        {
            using var db = _dbFactory.CreateDbContext();
            var reqEntity = await db.ExclusionRequests
                .Include(r => r.Attachments)
                .Include(r => r.Comments)
                .Include(r => r.Votes)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reqEntity == null)
            {
                var notFound = req.CreateResponse(System.Net.HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("Not found");
                return notFound;
            }

            var ok = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await ok.WriteAsJsonAsync(reqEntity);
            return ok;
        }

        [Function("ListRequests")]
        public async Task<HttpResponseData> ListRequests([HttpTrigger(AuthorizationLevel.Function, "get", Route = "requests")] HttpRequestData req)
        {
            using var db = _dbFactory.CreateDbContext();
            var q = db.ExclusionRequests.AsQueryable();
            var list = await q.OrderByDescending(r => r.CreatedAt).ToListAsync();
            var res = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await res.WriteAsJsonAsync(list);
            return res;
        }
    }
}
