using Microsoft.AspNetCore.Mvc;
using LocalREPOWikiDatabase.Utility;
using LocalREPOWikiDatabase.Views;
using Microsoft.AspNetCore.Http.HttpResults;

const string API_KEY = "123456"; // all very secure I know

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.IncludeFields = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

DatabaseHelper.Initialize();
DatabaseHelper.InitializeView();

// MONSTERS

app.MapGet("/api/monster/", () =>
{
    var monsters = DatabaseHelper.GetMonsters();

    return Results.Ok(monsters);
});

app.MapGet("/api/monster/{id}", (int id) =>
{
    var monster = DatabaseHelper.GetMonster(id);

    return Results.Ok(monster);
});

app.MapPost("/api/monster/", (MonsterRequest req) =>
{
    if (req.key != API_KEY)
        return Results.Unauthorized();

    var created = DatabaseHelper.CreateMonster(req.monster);

    if (created != -1)
        return Results.Ok(created);
    else
        return Results.NotFound();
});

app.MapPut ("/api/monster/{id}", (int id, MonsterRequest req) =>
{
    if (req.key != API_KEY)
        return Results.Unauthorized();

    req.monster.id = id;

    var updated = DatabaseHelper.UpdateMonster(req.monster);

    if (updated == -1)
        return Results.NotFound();
    else if (updated == -2)
        return Results.BadRequest();
    else
        return Results.Ok(updated);
});

app.MapDelete("/api/monster/{id}", (int id, [FromBody] Key key) =>
{
    if (key.key != API_KEY)
        return Results.Unauthorized();

    var created = DatabaseHelper.DeleteMonster(id);

    if (created == -1)
        return Results.NotFound();
    else if (created == -2)
        return Results.InternalServerError();
    else
        return Results.Ok();
});

// LOCATIONS

app.MapGet("/api/location/", () =>
{
    var locations = DatabaseHelper.GetLocations();

    return Results.Ok(locations);
});

app.MapGet("/api/location/{id}", (int id) =>
{
    var location = DatabaseHelper.GetLocation(id);

    if (location == null)
        return Results.NotFound();
    else
        return Results.Ok();
});

app.MapPost("/api/location/", (LocationRequest req) =>
{
    if (req.key != API_KEY)
        return Results.Unauthorized();

    var created = DatabaseHelper.CreateLocation(req.location);

    if (created != -1)
        return Results.Ok(created);
    else
        return Results.BadRequest();
});

app.MapPut("/api/location/{id}", (int id, LocationRequest req) =>
{
    if (req.key != API_KEY)
        return Results.Unauthorized();

    req.location.id = id;

    var created = DatabaseHelper.UpdateLocation(req.location);

    if (created == -1)
        return Results.NotFound();
    else if (created == -2)
        return Results.BadRequest();
    else
        return Results.Ok(created);
});

app.MapDelete("/api/location/{id}", (int id, [FromBody] Key key) =>
{
    if (key.key != API_KEY)
        return Results.Unauthorized();

    var created = DatabaseHelper.DeleteLocation(id);

    if (created == -1)
        return Results.NotFound();
    else if (created == -2)
        return Results.InternalServerError();
    else
        return Results.Ok(created);
});

// VALUABLES

app.MapGet("/api/valuable/", () =>
{
    var locations = DatabaseHelper.GetValuables();

    return Results.Ok(locations);
});

app.MapGet("/api/valuable/{id}", (int id) =>
{
    var location = DatabaseHelper.GetValuable(id);

    if (location == null)
        return Results.NotFound();
    else
        return Results.Ok();
});

app.MapPost("/api/valuable/", (ValuableRequest req) =>
{
    if (req.key != API_KEY)
        return Results.Unauthorized();

    var created = DatabaseHelper.CreateValuable(req.valuable);

    if (created != -1)
        return Results.Ok(created);
    else
        return Results.BadRequest();
});

app.MapPut("/api/valuable/{id}", (int id, ValuableRequest req) =>
{
    if (req.key != API_KEY)
        return Results.Unauthorized();

    req.valuable.id = id;

    var created = DatabaseHelper.UpdateValuable(req.valuable);

    if (created == -1)
        return Results.NotFound();
    else if (created == -2)
        return Results.BadRequest();
    else
        return Results.Ok(created);
});

app.MapDelete("/api/valuable/{id}", (int id, [FromBody] Key key) =>
{
    if (key.key != API_KEY)
        return Results.Unauthorized();

    var created = DatabaseHelper.DeleteValuable(id);

    if (created == -1)
        return Results.NotFound();
    else if (created == -2)
        return Results.InternalServerError();
    else
        return Results.Ok(created);
});

// SHOP ITEMS

app.MapGet("/api/shopitem/", () =>
{
    var items = DatabaseHelper.GetShopItems();

    var returnedItems = new List<object>();

    foreach (var item in items)
        returnedItems.Add((object)item);

    return Results.Ok(returnedItems);
});

app.MapGet("/api/shopitem/{id}", (int id) =>
{
    var item = DatabaseHelper.GetShopItem(id);

    if (item == null) return Results.NotFound();

    var returnedItem = (object)item;

    return Results.Ok(returnedItem);
});

app.MapPost("/api/shopitem/", (ShopItemRequest req) =>
{
    if (req.key != API_KEY)
        return Results.Unauthorized();

    var created = DatabaseHelper.CreateShopItem(req.shop_item);

    if (created != -1)
        return Results.Ok(created);
    else
        return Results.BadRequest();
});

app.MapPut("/api/shopitem/{id}", (int id, ShopItemRequest req) =>
{
    if (req.key != API_KEY)
        return Results.Unauthorized();

    req.shop_item.id = id;

    var created = DatabaseHelper.UpdateShopItem(req.shop_item);

    if (created == -1)
        return Results.NotFound();
    else if (created == -2)
        return Results.BadRequest();
    else
        return Results.Ok(created);
});

app.MapDelete("/api/shopitem/{id}", (int id, [FromBody] Key key) =>
{
    if (key.key != API_KEY)
        return Results.Unauthorized();

    var created = DatabaseHelper.DeleteShopItem(id);

    if (created == -1)
        return Results.NotFound();
    else if (created == -2)
        return Results.InternalServerError();
    else
        return Results.Ok(created);
});

// Required view

app.MapGet("/api/location/summary", () =>
{
    var summaries = DatabaseHelper.GetLocationSummaries();

    return Results.Ok(summaries);
});

app.Run();

record ShopItemRequest (string key, ShopItemFullView shop_item);
record ValuableRequest (string key, ValuableView valuable);
record LocationRequest (string key, LocationView location);
record MonsterRequest (string key, MonsterView monster);
record Key (string key);