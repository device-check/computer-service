using application.UseCases.ComputerPhysicalLocationUseCases;
using Asp.Versioning;
using domain.Entities;
using interface_adapters.Dtos.Building;
using interface_adapters.Dtos.ComputerPhysicalLocation;
using interface_adapters.Responses;
using Microsoft.AspNetCore.Mvc;

namespace interface_adapters.Controllers.v1
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ComputerPhysicalLocationController : ControllerBase
    {
        private readonly AddComputerPhysicalLocationUseCase _addComputerPhysicalLocationUseCase;
        private readonly GetComputerPhysicalLocationUseCase _getComputerPhysicalLocationUseCase;
        private readonly DeleteComputerPhysicalLocationUseCase _deleteComputerPhysicalLocationUseCase;
        private readonly GetComputerPhysicalLocationCountUseCase _getComputerPhysicalLocationCountUseCase;
        private readonly UpdateComputerPhysicalLocationUseCase _updateComputerPhysicalLocationUseCase;

        public ComputerPhysicalLocationController(
            AddComputerPhysicalLocationUseCase addComputerPhysicalLocationUseCase,
            GetComputerPhysicalLocationUseCase getComputerPhysicalLocationUseCase,
            DeleteComputerPhysicalLocationUseCase deleteComputerPhysicalLocationUseCase,
            GetComputerPhysicalLocationCountUseCase getComputerPhysicalLocationCountUseCase,
            UpdateComputerPhysicalLocationUseCase updateComputerPhysicalLocationUseCase)
        {
            _addComputerPhysicalLocationUseCase = addComputerPhysicalLocationUseCase;
            _getComputerPhysicalLocationUseCase = getComputerPhysicalLocationUseCase;
            _deleteComputerPhysicalLocationUseCase = deleteComputerPhysicalLocationUseCase;
            _getComputerPhysicalLocationCountUseCase = getComputerPhysicalLocationCountUseCase;
            _updateComputerPhysicalLocationUseCase = updateComputerPhysicalLocationUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ComputerPhysicalLocationReadDto>>>> ListAsync(
            [FromQuery] int page=1,
            [FromQuery] int pageSize = 10)
        {
            var computerPhysicalLocations = await _getComputerPhysicalLocationUseCase.ExecuteAsync(page, pageSize);
            var computerPhysicalLocationsDto = computerPhysicalLocations
                .Select(cpl => new ComputerPhysicalLocationReadDto
                {
                    id_computer_physical_location = cpl.GetId().ToString(),
                    Campus = new() { 
                        id_campus = cpl.GetCampus().GetId().ToString(), 
                        Name = cpl.GetCampus().GetName() 
                    },
                    Building = new() { 
                        id_building = cpl.GetBuilding().GetId().ToString(), 
                        Name = cpl.GetBuilding().GetName() 
                    },
                    Floor = cpl.GetFloor(),
                    Room = new() { 
                        id_room = cpl.GetRoom().GetId().ToString(), 
                        Name = cpl.GetRoom().GetName() 
                    }
                }).ToList();

            int computerPhysicalLocationCount = await _getComputerPhysicalLocationCountUseCase.ExecuteAsync();
            int totalPages = (int)Math.Ceiling((double)computerPhysicalLocationCount / pageSize);

            return Ok(new ApiResponse<List<ComputerPhysicalLocationReadDto>>
            {
                Data= computerPhysicalLocationsDto,
                MetaData = new()
                {
                    Pagination = new()
                    {
                        CurrentPage=page,
                        PageSize=pageSize,
                        TotalItems=computerPhysicalLocationCount,
                        TotalPages=totalPages
                    }
                }
            });
        }

        [HttpGet("{id:Guid}")]
        public async Task<ActionResult<ApiResponse<ComputerPhysicalLocationReadDto>>> ListByIdAsync(Guid id)
        {
            var computerPhysicalLocation = await _getComputerPhysicalLocationUseCase.ExecuteAsync(id);
            if (computerPhysicalLocation is null)
                return NotFound();

            var computerPhysicalLocationDto = new ComputerPhysicalLocationReadDto
            {
                id_computer_physical_location = computerPhysicalLocation.GetId().ToString(),
                Campus = new()
                {
                    id_campus = computerPhysicalLocation.GetCampus().GetId().ToString(),
                    Name = computerPhysicalLocation.GetCampus().GetName()
                },
                Building = new()
                {
                    id_building = computerPhysicalLocation.GetBuilding().GetId().ToString(),
                    Name = computerPhysicalLocation.GetBuilding().GetName()
                },
                Floor = computerPhysicalLocation.GetFloor(),
                Room = new()
                {
                    id_room = computerPhysicalLocation.GetRoom().GetId().ToString(),
                    Name = computerPhysicalLocation.GetRoom().GetName()
                }
            };

            return Ok(new ApiResponse<ComputerPhysicalLocationReadDto>
            {
                Data = computerPhysicalLocationDto,
                MetaData = new()
                {
                    Pagination = new()
                    {
                        CurrentPage = 1,
                        PageSize = 1,
                        TotalItems = 1,
                        TotalPages = 1
                    }
                }
            });
        }

        [HttpPost]
        public async Task<ActionResult> AddAsync([FromBody] ComputerPhysicalLocationCreateDto computerPhysicalLocationCreateDto)
        {
            var computerPhysicalLocation = new ComputerPhysicalLocation(
                computerPhysicalLocationCreateDto.IdCampus,
                computerPhysicalLocationCreateDto.IdBuilding,
                computerPhysicalLocationCreateDto.FloorNumber,
                computerPhysicalLocationCreateDto.IdRoom);

            await _addComputerPhysicalLocationUseCase.ExecuteAsync(computerPhysicalLocation);
            computerPhysicalLocation = await _getComputerPhysicalLocationUseCase.ExecuteAsync(computerPhysicalLocation.GetId());
            var computerPhysicalLocationReadDto = new ComputerPhysicalLocationReadDto
            {
                id_computer_physical_location = computerPhysicalLocation.GetId().ToString(),
                Campus = new()
                {
                    id_campus = computerPhysicalLocation.GetCampus().GetId().ToString(),
                    Name = computerPhysicalLocation.GetCampus().GetName()
                },
                Building = new()
                {
                    id_building = computerPhysicalLocation.GetBuilding().GetId().ToString(),
                    Name = computerPhysicalLocation.GetBuilding().GetName()
                },
                Floor = computerPhysicalLocation.GetFloor(),
                Room = new()
                {
                    id_room = computerPhysicalLocation.GetRoom().GetId().ToString(),
                    Name = computerPhysicalLocation.GetRoom().GetName()
                }
            };

            return CreatedAtRoute(
                nameof(ListByIdAsync),
                new
                {
                    id = computerPhysicalLocation.GetId()
                },
                computerPhysicalLocationReadDto);
        }

        [HttpPatch("{id:Guid}")]
        public async Task<ActionResult> UpdateAsync(Guid id, [FromBody] ComputerPhysicalLocationUpdateDto updateDto)
        {
            await _updateComputerPhysicalLocationUseCase.ExecuteAsync(
                id,
                updateDto.IdCampus,
                updateDto.IdBuilding,
                updateDto.FloorNumber,
                updateDto.IdRoom);

            return NoContent();
        }

        [HttpDelete("{id:Guid}")]
        public async Task<ActionResult> DeleteAsync(Guid id)
        {
            await _deleteComputerPhysicalLocationUseCase.ExecuteAsync(id);

            return NoContent();
        }
    }
}
