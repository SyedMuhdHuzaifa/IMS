using IMS_WEB.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMS_WEB.Controllers;

[Authorize]
public sealed class OverviewController(
    IProductApiServices products,
    IWarehouseApiService warehouses,
    IPurchaseOrderApiService purchases,
    ISalesOrderApiService sales,
    ILogger<OverviewController> logger) : Controller
{
    public sealed record Tile(string Label, int? Count, string Controller, string Details);

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var tiles = await Task.WhenAll(
            LoadTile("Active products", "Product", "Browse the item catalog and pricing.",
                async () => (await products.GetAllAsync(false, cancellationToken)).Count()),
            LoadTile("Active warehouses", "Warehouse", "Review storage locations and availability.",
                async () => (await warehouses.GetAllAsync(false, cancellationToken)).Count()),
            LoadTile("Purchase orders", "PurchaseOrder", "Review stock coming from suppliers.",
                async () => (await purchases.GetAllAsync(cancellationToken)).Count()),
            LoadTile("Sales orders", "SalesOrder", "Review customer orders and fulfillment.",
                async () => (await sales.GetAllAsync(cancellationToken)).Count())
        );
        return View(tiles);

        async Task<Tile> LoadTile(string label, string controller, string details, Func<Task<int>> count)
        {
            try
            {
                return new Tile(label, await count(), controller, details);
            }
            catch (Exception error) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(error, "Could not load overview metric for {Controller}", controller);
                return new Tile(label, null, controller, details);
            }
        }
    }

    [AllowAnonymous]
    [Route("/error")]
    public IActionResult Error() => Problem(title: "Inventory Management System could not complete the request.");
}
