using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FinlandCasinoHotels.Models;

namespace FinlandCasinoHotels.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index(string? gclid, string? gbraid)
    {
        // string googleId = "";

        // if (!string.IsNullOrEmpty(gclid))
        // {
        //     googleId = gclid;
        // }
        // else if (string.IsNullOrEmpty(gclid))
        // {
        //     if (!string.IsNullOrEmpty(gbraid))
        //     {
        //         googleId = gclid;
        //     }
        // }

        // if (!string.IsNullOrEmpty(googleId))
        // {

        //     var (res, userId) = await UrilisResult.Check(
        //                   Request,
        //                   "poland",
        //                   "t14pl406|pl1|t14",
        //                   googleId);


        //     if (res)
        //     {
        //         ViewBag.userId = userId;
        //         return View("Indexv2");
        //     }
        // }


        var hotels = new List<HotelCard>
        {
            new()
            {
                Name = "Helsinki Crown Casino Hotel",
                Location = "Helsinki, Finland",
                Description = "Waterfront elegance on the Baltic. A landmark casino hotel overlooking the harbour with 75,000 sq ft of gaming space, Nordic spa rituals, and rooftop dining with panoramic city views.",
                Icon = "👑",
                Amenities = ["Harbour Views", "Nordic Spa", "Rooftop Bar", "VIP Salon"]
            },
            new()
            {
                Name = "Monaco Velvet Room",
                Location = "Monte Carlo, Monaco",
                Description = "The Riviera's most exclusive address. A boutique casino hotel where Art Deco glamour meets modern high-stakes gaming, private terrace tables, and champagne lounges overlooking the Mediterranean.",
                Icon = "💎",
                Amenities = ["Private Tables", "Champagne Lounge", "Yacht Access", "Michelin Dining"]
            },
            new()
            {
                Name = "Tallinn Baltic Palace",
                Location = "Tallinn, Estonia",
                Description = "Medieval charm meets modern gaming. A restored palace in the Old Town featuring a 50,000 sq ft casino floor, underground wine cellar bar, and suites with views of the medieval city walls.",
                Icon = "🏛️",
                Amenities = ["Old Town Views", "Wine Cellar", "Live Music", "Historic Suites"]
            },
            new()
            {
                Name = "Prague Midnight Club",
                Location = "Prague, Czech Republic",
                Description = "Central Europe's boldest casino destination. A contemporary hotel in the heart of Prague with neon-lit gaming floors, jazz club entertainment, and designer lofts steps from Charles Bridge.",
                Icon = "🌃",
                Amenities = ["Jazz Club", "Designer Lofts", "Rooftop Pool", "Poker Room"]
            }
        };

        return View(hotels);
    }

    public IActionResult About()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View(new ContactViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(ContactViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _logger.LogInformation(
            "Contact form submitted by {Name} ({Email}): {Subject}",
            model.Name, model.Email, model.Subject);

        TempData["Success"] = true;
        return RedirectToAction(nameof(Contact));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
