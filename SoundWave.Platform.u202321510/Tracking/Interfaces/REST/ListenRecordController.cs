using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Platform.u202321510.Tracking.Domain.Services;
using SoundWave.Platform.u202321510.Tracking.Interfaces.REST.Resources;
using SoundWave.Platform.u202321510.Tracking.Interfaces.REST.Transform;

namespace SoundWave.Platform.u202321510.Tracking.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class ListenRecordController(
    IListenRecordsCommandService listenRecordsCommandService
    ): ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateListenRecord([FromBody] CreateListenRecordResource resource)
    {
        var listenRecordCommand = CreateListenRecordCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await listenRecordsCommandService.Handle(listenRecordCommand);
        if (result is null) return BadRequest();
        return Ok(result);
    }
}