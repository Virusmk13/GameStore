// Controllers/GamesController.cs
using GameStoreApi.DTOs;
using GameStoreApi.Models;
using GameStoreApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace GameStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly GameService _service;

        public GamesController()
        {
            _service = new GameService();
        }

        [HttpPost]
        public IActionResult CreateGame([FromBody] GameCreateDto dto)
        {
            try
            {
                var game = _service.CreateGame(dto);
                return Ok(game);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetGame(int id)
        {
            var game = _service.GetGameById(id);
            return game == null ? NotFound() : Ok(game);
        }

        [HttpPost("{id}/reviews")]
        public IActionResult AddReview(int id, [FromBody] ReviewCreateDto dto)
        {
            try
            {
                _service.AddReview(id, dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("{id}/downloads")]
        public IActionResult RegisterDownload(int id, [FromBody] string userId)
        {
            try
            {
                _service.RegisterDownload(id, userId);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("{id}/recommend/{recId}")]
        public IActionResult AddRecommendation(int id, int recId)
        {
            try
            {
                _service.AddRecommendation(id, recId);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string title)
        {
            return Ok(_service.SearchGames(title));
        }
    }
}
