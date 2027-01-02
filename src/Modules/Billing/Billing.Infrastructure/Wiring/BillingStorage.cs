using FabricPilot.Modules.Billing.Application;
using FabricPilot.Modules.Billing.Infrastructure.Pdf;

namespace Microsoft.Extensions.DependencyInjection;

public static class BillingStorage
{
    extension(IServiceCollection services)
    {
        /// <summary>The PDF renderer, which keeps no state.</summary>
        public IServiceCollection AddBillingStorage() =>
            services.AddSingleton<IInvoicePdfRenderer, PdfSharpInvoiceRenderer>();
    }
}
