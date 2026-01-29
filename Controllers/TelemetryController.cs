using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TelemetryController : ControllerBase
    {
        List<Telemetry> dataList;

        public TelemetryController()
        {
            dataList = new List<Telemetry>();
        }

        [HttpPost(Name = "PostTelemetry")]
        public IActionResult Post(Telemetry data)
        {
            try
            {
                if (data == null)
                {
                    return BadRequest("Data is required");
                }

                if (string.IsNullOrWhiteSpace(data.ClientId) || string.IsNullOrWhiteSpace(data.Timestamp))
                {
                    return BadRequest("ClientId and Timestamp is required");
                }

                dataList.Add(data);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet(Name = "GetTelemetry")]
        public ActionResult<string> Get(string clientId)
        {
            try
            {
                var data = dataList?.Where(x => x.ClientId == clientId).OrderByDescending(x => x.Timestamp).FirstOrDefault();

                if (data == null)
                {
                    return NotFound();
                }

                if (data.CpuUsage > 85 || data.MemoryUsage > 90)
                {
                    return Ok("High Resource Usage");
                }
                else if (data.DiskErrors > 5)
                {
                    return Ok("Disk Issues Detected");
                }
                else if (data.NetworkLatency > 200)
                {
                    return Ok("Network Latency High");
                }

                return Ok("Normal");
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}
