using Ecommerce.ProductService.SQL.Deployment.Extensions;
using Microsoft.Extensions.Configuration;

new ConfigurationBuilder()
    .SetupConfiguration()
    .ExecuteDbUp();