using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Platform.u202321510.Assignments.Domain.model.Queries;
using SoundWave.Platform.u202321510.Assignments.Domain.Services.Queries;

namespace SoundWave.Platform.u202321510.Assignments.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class DevicesController(
    IDevicesQueryService devicesQueryService
    ): ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllDevices()
    {
        var getAllDevicesQuery = new GetAllDevicesQuery();
        var devices = await devicesQueryService.Handle(getAllDevicesQuery);
        return Ok(devices);
    }
}