using application.UseCases.ComputerTypeUseCases;
using application.UseCases.ComputerUseCases;
using Asp.Versioning;
using domain.Entities;
using interface_adapters.Dtos.Computer;
using interface_adapters.Responses;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.NetworkInformation;

namespace interface_adapters.Controllers.v1
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ComputerController : ControllerBase
    {
        private readonly GetComputerCountUseCase _getComputerCountUseCase;
        private readonly GetComputerUseCase _getComputerUseCase;
        private readonly AddComputerUseCase _addComputerUseCase;
        private readonly DeleteComputerUseCase _deleteComputerUseCase;
        private readonly UpdateComputerUseCase _updateComputerUseCase;
        private readonly GetComputerTypeUseCase _getComputerTypeUseCase;
        private readonly GetComputerPowerStatusUseCase _getComputerPowerStatusUseCase;

        public ComputerController(GetComputerUseCase getComputerUseCase, AddComputerUseCase addComputerUseCase, DeleteComputerUseCase deleteComputerUseCase, GetComputerCountUseCase getComputerCountUseCase, UpdateComputerUseCase updateComputerUseCase, GetComputerTypeUseCase getComputerTypeUseCase, GetComputerPowerStatusUseCase getComputerPowerStatusUseCase)
        {
            _getComputerUseCase = getComputerUseCase;
            _addComputerUseCase = addComputerUseCase;
            _deleteComputerUseCase = deleteComputerUseCase;
            _getComputerCountUseCase = getComputerCountUseCase;
            _updateComputerUseCase = updateComputerUseCase;
            _getComputerTypeUseCase = getComputerTypeUseCase;
            _getComputerPowerStatusUseCase = getComputerPowerStatusUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<ComputerReadDto>>>> ListAllAsync(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var computers = await _getComputerUseCase.ExecuteAsync(page, pageSize);
            var computersReadDto = computers.Select(c => new ComputerReadDto
            {
                id_computer = c.GetId().ToString(),
                ComputerIpv4Address = c.GetIpv4Address().ToString(),
                ComputerMacAddress = c.GetMacAddress().ToString(),
                ComputerPowerStatus = c.GetPowerStatus().GetStatus(),
                ComputerType = c.GetComputerType().GetName(),
                ComputerPhysicalLocation = new()
                {
                    id_computer_physical_location = c.GetComputerPhysicalLocation().GetId().ToString(),
                    Campus = new() { 
                        id_campus = c.GetComputerPhysicalLocation().GetCampus().GetId().ToString(), 
                        Name = c.GetComputerPhysicalLocation().GetCampus().GetName() 
                    },
                    Building = new() { 
                        id_building = c.GetComputerPhysicalLocation().GetBuilding().GetId().ToString(),
                        Name = c.GetComputerPhysicalLocation().GetBuilding().GetName() 
                    },
                    Floor = c.GetComputerPhysicalLocation().GetFloor(),
                    Room = new() { 
                        id_room = c.GetComputerPhysicalLocation().GetRoom().GetId().ToString(),
                        Name = c.GetComputerPhysicalLocation().GetRoom().GetName() 
                    }
                }
            }).ToList();

            int computersCount = await _getComputerCountUseCase.ExecuteAsync();
            int totalPages = (int)Math.Ceiling((double) computersCount / pageSize);

            return Ok(new ApiResponse<List<ComputerReadDto>>()
            {
                Data = computersReadDto,
                MetaData = new()
                {
                    Pagination = new()
                    {
                        CurrentPage = page,
                        PageSize = pageSize,
                        TotalItems = computersCount,
                        TotalPages = totalPages
                    }
                }
            });
        }

        [HttpGet("{id:Guid}")]
        public async Task<ActionResult<ApiResponse<ComputerReadDto>>> ListByIdAsync(Guid id)
        {
            var computer = await _getComputerUseCase.ExecuteAsync(id);
            if (computer is null)
                return NotFound();

            var computerReadDto = new ComputerReadDto
            {
                ComputerIpv4Address = computer.GetIpv4Address().ToString(),
                ComputerMacAddress = computer.GetMacAddress().ToString(),
                ComputerType = computer.GetComputerType().GetName(),
                ComputerPowerStatus = computer.GetPowerStatus().GetStatus(),
                ComputerPhysicalLocation = new()
                {
                    id_computer_physical_location = computer.GetComputerPhysicalLocation().GetId().ToString(),
                    Campus = new() {
                        id_campus = computer.GetComputerPhysicalLocation().GetCampus().GetId().ToString(),
                        Name = computer.GetComputerPhysicalLocation().GetCampus().GetName()
                    },
                    Building = new() {
                        id_building = computer.GetComputerPhysicalLocation().GetBuilding().GetId().ToString(),
                        Name = computer.GetComputerPhysicalLocation().GetBuilding().GetName() 
                    },
                    Floor = computer.GetComputerPhysicalLocation().GetFloor(),
                    Room = new() {
                        id_room = computer.GetComputerPhysicalLocation().GetRoom().GetId().ToString(),
                        Name = computer.GetComputerPhysicalLocation().GetRoom().GetName() 
                    }
                }
            };

            return Ok(new ApiResponse<ComputerReadDto>()
            {
                Data = computerReadDto,
                MetaData = new() 
                {
                    Pagination = new()
                    {
                        CurrentPage = 1,
                        TotalItems = 1,
                        PageSize = 1,
                        TotalPages = 1
                    }                    
                }
            });
        }

        [HttpPost]
        public async Task<ActionResult> AddAsync([FromBody] ComputerCreateDto computerCreateDto)
        {
            ComputerType computerType = await _getComputerTypeUseCase.ExecuteAsync("IDENTIFICANDO");
            ComputerPowerStatus computerPowerStatus = await _getComputerPowerStatusUseCase.ExecuteAsync("IDENTIFICANDO");


            var computer = new Computer(
                computerType.GetId(),
                computerPowerStatus.GetId(), //IMPROVISADO!!
                computerCreateDto.IdComputerPhysicalLocation,
                computerPowerStatus.GetId(),
                PhysicalAddress.Parse(computerCreateDto.ComputerMacAddress),
                IPAddress.Parse(computerCreateDto.ComputerIpv4Address)
                );

            await _addComputerUseCase.ExecuteAsync(computer);
            //var computerReadDto = await ListByIdAsync(computer.GetId());
            var computerReadDto = await _getComputerUseCase.ExecuteAsync(computer.GetId());

            return CreatedAtRoute(nameof(ListByIdAsync), new { id = computer.GetId() }, computerReadDto);
        }

        [HttpPatch("{id:Guid}")]
        public async Task<ActionResult> UpdateAsync(Guid id, [FromBody] ComputerUpdateDto computerUpdateDto)
        {
            PhysicalAddress? computerMacAddress = null;
            IPAddress? computerIpv4Address = null;

            if (computerUpdateDto.ComputerMacAddress is not null)
                computerMacAddress = PhysicalAddress.Parse(computerUpdateDto.ComputerMacAddress);

            if (computerUpdateDto.ComputerIpv4Address is not null)
                computerIpv4Address = IPAddress.Parse(computerUpdateDto.ComputerIpv4Address);

            await _updateComputerUseCase.ExecuteAsync(
                id: id,
                id_support: id, //IMPROVISADO!!
                id_computer_physical_location: computerUpdateDto.IdComputerPhysicalLocation,
                id_computer_type: null,
                id_computer_power_status: null,
                computerMacAddress: computerMacAddress,
                computerIpv4Address: computerIpv4Address);

            return NoContent();
        }

        [HttpDelete("{id:Guid}")]
        public async Task<ActionResult> DeleteAsync(Guid id)
        {
            await _deleteComputerUseCase.ExecuteAsync(id);

            return NoContent();
        }

    }
}
