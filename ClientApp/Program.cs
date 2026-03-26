using ClientApp.Services;
using ClientApp.UI;

var client = new ProductApiClient("http://localhost:8080");
var menu = new ConsoleMenu(client);
await menu.RunAsync();