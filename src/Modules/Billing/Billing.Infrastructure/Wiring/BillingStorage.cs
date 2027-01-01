using FabricPilot.Modules.Billing.Application;
using FabricPilot.Modules.Billing.Infrastructure.Pdf;

namespace Microsoft.Extensions.DependencyInjection;

public static class BillingStorage
{
    /// <summary>The PDF renderer, which keeps no state.</summary>
    public static IServiceCollection AddBillingStorage(this IServiceCollection services) =>
        services.AddSingleton<IInvoicePdfRenderer, PdfSharpInvoiceRenderer>();
}
