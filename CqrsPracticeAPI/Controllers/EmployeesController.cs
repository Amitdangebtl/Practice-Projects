using CqrsPracticeAPI.Commands;
using CqrsPracticeAPI.Handlers;
using CqrsPracticeAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CqrsPracticeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly CreateEmployeeHandler _createHandler;
        private readonly GetAllEmployeesHandler _getAllHandler;
        private readonly UpdateEmployeeHandler _updateHandler;
        private readonly DeleteEmployeeHandler _deleteHandler;

        public EmployeesController(
            CreateEmployeeHandler createHandler,
            GetAllEmployeesHandler getAllHandler, UpdateEmployeeHandler updateHandler, DeleteEmployeeHandler deleteHandler)
        {
            _createHandler = createHandler;
            _getAllHandler = getAllHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
           
        }
        [HttpPost]
        public IActionResult Create(CreateEmployeeCommand employee)
        {
            _createHandler.Create(employee);
            return Ok("Created New Employee !!");
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _getAllHandler.GetAllEmployees();
            return Ok(data);
        }

        [HttpPut]
        public IActionResult Update(UpdateEmployeeCommand command)
        {
            _updateHandler.Handle(command);
            return Ok("Update Employee !!!");
        }
        [HttpDelete]
        public IActionResult Delete(DeleteEmployeeCommand command)
        {
            _deleteHandler.Handler(command);
            return Ok("Delete Employee !!!");
        }
    }
}
