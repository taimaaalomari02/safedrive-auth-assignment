using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;

namespace SafeDrive.Api.Controllers
{
    //Only Admins can view and manage score rules (penalty points and active status).
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ScoreRulesController(IScoreRuleService scoreRuleService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ScoreRuleResponseDto>>> GetAll()
        {
            var rules = await scoreRuleService.GetAllAsync();
            return Ok(rules);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ScoreRuleResponseDto>> GetById(int id)
        {
            var rule = await scoreRuleService.GetByIdAsync(id);
            return Ok(rule);
        }

        [HttpPost]
        public async Task<ActionResult<ScoreRuleResponseDto>> Create([FromBody] CreateScoreRuleDto dto)
        {
            var created = await scoreRuleService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ScoreRuleResponseDto>> Update(int id, [FromBody] UpdateScoreRuleDto dto)
        {
            var updated = await scoreRuleService.UpdateAsync(id, dto);
            return Ok(updated);
        }
    }
}