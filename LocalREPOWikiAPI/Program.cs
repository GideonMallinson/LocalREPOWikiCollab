using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/enemy/{id}", (int id) =>
{
    var result = """
    {
    	"image": "banger.png",
    	"name": "Banger",
    	"level": 2,
    	"damage": [
    		{
    			"type": "Explosion (Attack)",
    			"amount": 30
    		},
    {
    		"type": "Explosion (Death)",
    		"amount": 15
    	}
    ],
    "detection": ["Line of Sight", "Proximity", "Touch"],
    "strength_breakpoint": 0,
    "mass": 1.5,
    "weight": 0,
    "ability": "Ignites its fuse after spotting a player, exploding after some time.",
    "crouched_attack": true,
    "min_orb_value": 0,
    "max_orb_value": 0,
    "behavior": "The Banger's spawn in groups of three (six if replacing a level 3 Monster on levels 1-3) and they will roam around aimlessly, but usually together.\nIf a Banger is alerted by a semibot, its fuse ignites, and it charges at the nearest semibot before blowing up after 14-15 seconds.\nOnce the Banger's fuse is ignited, it is irreversible and an explosion is guaranteed.\nIf a semibot is caught anywhere in the blast, they will be launched away, but if too close into the blast, they also take 30 damage.\nWhen a Banger dies while its fuse is ignited, it will do a death explosion, which is smaller and weaker than its normal explosion. If its fuse wasnt ignited, the Banger will die normally with no explosion.\nIn the Bangers death explosion, it will launch away semibots caught in the blast, and also deals 15 damage to them if they were too close into the blast.\nIf a Bangers explosion accidentally hits another Banger in any way, they will also explode, doing a regular explosion.",
    "tips": [
    "Players can avoid collateral damage by distancing themselves from your teammates and valuables if a group of Bangers is giving chase.",
    "Bangers have three fuse sounds: a weak fuse (~10 seconds), a strong fuse (~4 seconds) and a final warning where they yell shortly before exploding.",
    	"If a Banger loses the player while its fuse is ignited, it will stay ignited even when roaming around and being idle, sometimes it may even get close to another monster or Banger and accidentally explode them.",
    	"Slamming an ignited Banger twice and then throwing it is a simple way to get rid of it, or even use it as a small grenade.",
    	"Going up a staircase will significantly slow down a Banger as it has to jump up each individual step. If a player is high enough, they won't be able to follow them in time, and will just explode on the steps."
    ],
    "id": 4
    }
    """;
    return result;
});

app.MapGet("/api/location/{id}", (int id) =>
{
    var result = """
    {
    	"image": "manor.png",
    	"name": "Headman Manor",
    "description": "It features a mansion/manor tile set with unique decorations for the level, including candles, box televisions, paintings, clocks and pipes.\nSome rooms have valuables spawn in high locations, which require double jumps, normal jumps, or cleverly placed props to grab.",
    "encountering_type": "Normal Location",
    "id": 4
    }
    """;
    return result;
});

app.Run();
