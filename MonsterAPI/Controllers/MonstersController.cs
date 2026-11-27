using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using MonsterAPI.Models;

namespace MonsterAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MonstersController : ControllerBase
    {
        private readonly IDbConnection _dbConnection;

        public MonstersController(IDbConnection db)
        {
            _dbConnection = db;
        }

        //CRUD

        // GET: api/monsters
        [HttpGet]
        public async Task<ActionResult> GetMonsters()
        {
            try
            {
                var monsters = await _dbConnection.QueryAsync<Monster>("SELECT * FROM Monsters");
                return Ok(monsters);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.ToString());
            }
        }

        //PATCH: api/monsters/{id}
        [HttpPatch("{id}")]
        public async Task<ActionResult> UpdateMonster(int id, [FromBody] Monster monster)
        {
            var existingMonster = await _dbConnection.QueryFirstOrDefaultAsync<Monster>("SELECT * FROM Monsters WHERE MonsterId = @Id", new { Id = id });

            if (existingMonster == null)
            {
                return NotFound();
            }

            monster.MonsterId = id;
            await _dbConnection.ExecuteAsync("UPDATE Monsters SET Image = @Image, Name = @Name, Number = @Number, Type = @Type, Price = @Price, Taste = @Taste, Mark = @Mark, Date = @Date, Design = @Design WHERE MonsterId = @Id", monster);

            return Ok(monster);
        }
    }
}
