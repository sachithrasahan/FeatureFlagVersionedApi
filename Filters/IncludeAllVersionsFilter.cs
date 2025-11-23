using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace FeatureFlagVersionedApi.Filters
{
    public class IncludeAllVersionsFilter : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            
        }
    }
}
