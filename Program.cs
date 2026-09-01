using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/slow/delay", async () =>
{
    await Task.Delay(200);

    var html = @"
 <html>
          <h1> Slowness Demo</h1>
        <div>The response completed asynchronously without blocking the request thread</div>
  
 </html>";

    return Results.Content(html, "text/html");
});




app.Run();
