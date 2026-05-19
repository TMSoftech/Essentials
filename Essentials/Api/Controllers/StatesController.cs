using Essentials.Core.Entities;
using Essentials.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Essentials.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StatesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public StatesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var states = await _unitOfWork.Repository<StateMaster>().GetAllAsync();
            var result = states.Where(s => s.isactive).Select(s => new
            {
                s.stateid,
                s.statename,
                s.statecode,
                s.country
            }).OrderBy(s => s.statename);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var state = await _unitOfWork.Repository<StateMaster>().GetByIdAsync(id);
            if (state == null)
                return NotFound();

            return Ok(new
            {
                state.stateid,
                state.statename,
                state.statecode,
                state.country
            });
        }
    }
}
