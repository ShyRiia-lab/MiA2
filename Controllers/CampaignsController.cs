using Crowdfunding_Platform2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CampaignsController : ControllerBase
{
    private readonly ICampaignService _campaignService;

    public CampaignsController(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CampaignResponseDto>>> GetCampaigns()
    {
        var campaigns = await _campaignService.GetAllCampaignsAsync();
        return Ok(campaigns);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CampaignResponseDto>> GetCampaignById(string id)
    {
        var campaign = await _campaignService.GetCampaignByIdAsync(id);
        if (campaign == null)
        {
            return NotFound(new { message = "Кампанію не знайдено" });
        }
        return Ok(campaign);
    }
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<CampaignResponseDto>> CreateCampaign([FromBody] CreateCampaignDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var createdCampaign = await _campaignService.CreateCampaignAsync(createDto);
            return CreatedAtAction(nameof(GetCampaignById), new { id = createdCampaign.Id }, createdCampaign);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    [Authorize]
    [HttpPost("{id}/fund")]
    public async Task<IActionResult> FundCampaign(string id, [FromBody] FundCampaignRequestDto request)
    {
        var result = await _campaignService.FundCampaignAsync(id, request.Amount);
        if (!result)
        {
            return BadRequest(new { message = "Не вдалося внести кошти (кампанія не знайдена або не активна)" });
        }
        return Ok(new { message = "Внесок успішно зараховано" });
    }
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCampaign(string id, [FromBody] UpdateCampaignDto updateDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _campaignService.UpdateCampaignAsync(id, updateDto);
        if (!result)
            return NotFound(new { message = "Кампанію не знайдено" });

        return NoContent();
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCampaign(string id)
    {
        var result = await _campaignService.DeleteCampaignAsync(id);
        if (!result)
            return NotFound(new { message = "Кампанію не знайдено" });

        return NoContent();
    }
}