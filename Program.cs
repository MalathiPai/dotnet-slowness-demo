using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/slow/delay", () =>
{
    Thread.Sleep(10000);

    var html = @"
 <html>
          <h1> Slowness Demo</h1>
        <div>The response took 10 seconds to complete</div>
  
 </html>";

    return Results.Content(html, "text /html");
});




app.Run();
