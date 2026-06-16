using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyControllerApi.Data;
using MyControllerApi.Entities;

namespace MyControllerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperHeroController : ControllerBase
    {
        private readonly DataContext _context;

        public SuperHeroController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetHeroes()
        {
            var heroes = await _context.SuperHeroes.ToListAsync();

            return Ok(heroes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHero(int id)
        {
            var hero = await _context.SuperHeroes.FindAsync(id);

            if (hero is null)
            {
                return NotFound();
            }

            return Ok(hero);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHero(SuperHeroEntity hero)
        {
            _context.SuperHeroes.Add(hero);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetHero), new { id = hero.Id }, hero);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHero(int id, SuperHeroEntity hero)
        {
            if (id != hero.Id)
            {
                return BadRequest();
            }

            var existingHero = await _context.SuperHeroes.FindAsync(id);

            if (existingHero is null)
            {
                return NotFound();
            }

            existingHero.FirstName = hero.FirstName;
            existingHero.LastName = hero.LastName;
            existingHero.Place = hero.Place;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHero(int id)
        {
            var hero = await _context.SuperHeroes.FindAsync(id);

            if (hero is null)
            {
                return NotFound();
            }

            _context.SuperHeroes.Remove(hero);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}