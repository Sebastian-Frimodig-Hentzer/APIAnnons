using APIAnnons.Data;
using APIAnnons.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIAnnons.Controllers;

[ApiController]
[Route("Ads")]
public class AdsController(AdsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Ad>>> GetAll()
    {
        return await db.Ads.AsNoTracking().ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Ad>> GetById(int id)
    {
        var ad = await db.Ads.AsNoTracking().SingleOrDefaultAsync(ad => ad.Id == id);
        if (ad is null)
        {
            return NotFound();
        }

        return ad;
    }

    [HttpPost]
    public async Task<ActionResult<Ad>> Create(AdRequest request)
    {
        var ad = new Ad
        {
            Title = request.Title,
            Description = request.Description,
            Price = request.Price
        };

        db.Ads.Add(ad);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = ad.Id }, ad);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AdRequest request)
    {
        var updated = await db.Ads.Where(ad => ad.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(ad => ad.Title, request.Title)
                .SetProperty(ad => ad.Description, request.Description)
                .SetProperty(ad => ad.Price, request.Price));

        return updated == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await db.Ads.Where(ad => ad.Id == id).ExecuteDeleteAsync();

        return deleted == 0 ? NotFound() : NoContent();
    }

    public record AdRequest(string Title, string Description, decimal Price);
}
