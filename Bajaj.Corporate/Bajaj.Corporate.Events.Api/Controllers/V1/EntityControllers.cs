using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/organizations")]
public sealed class OrganizationsController(IEntityService<Organization> service) : EntityControllerBase<Organization>(service) { }

[Route("api/v{version:apiVersion}/departments")]
public sealed class DepartmentsController(
    IEntityService<Department> service,
    IRepository<Organization> organizations) : EntityControllerBase<Department>(service)
{
    [HttpPost]
    public override async Task<ActionResult<Department>> Create([FromBody] Department entity, CancellationToken cancellationToken)
    {
        if (!await OrganizationExists(entity.OrganizationId, cancellationToken))
        {
            ModelState.AddModelError(nameof(Department.OrganizationId), "OrganizationId must reference an existing organization.");
            return ValidationProblem(ModelState);
        }

        return await base.Create(entity, cancellationToken);
    }

    [HttpPut("{id:int}")]
    public override async Task<IActionResult> Update(int id, [FromBody] Department entity, CancellationToken cancellationToken)
    {
        if (!await OrganizationExists(entity.OrganizationId, cancellationToken))
        {
            ModelState.AddModelError(nameof(Department.OrganizationId), "OrganizationId must reference an existing organization.");
            return ValidationProblem(ModelState);
        }

        return await base.Update(id, entity, cancellationToken);
    }

    private async Task<bool> OrganizationExists(int organizationId, CancellationToken cancellationToken) =>
        organizationId > 0 && await organizations.GetByIdAsync(organizationId, cancellationToken) is not null;
}

[Route("api/v{version:apiVersion}/employees")]
public sealed class EmployeesController(IEntityService<Employee> service) : EntityControllerBase<Employee>(service) { }

[Route("api/v{version:apiVersion}/event-categories")]
public sealed class EventCategoriesController(IEntityService<EventCategory> service) : EntityControllerBase<EventCategory>(service) { }

[Route("api/v{version:apiVersion}/venues")]
public sealed class VenuesController(IEntityService<Venue> service) : EntityControllerBase<Venue>(service) { }

[Route("api/v{version:apiVersion}/events")]
public sealed class EventsController(IEntityService<CorporateEvent> service) : EntityControllerBase<CorporateEvent>(service) { }

[Route("api/v{version:apiVersion}/event-sessions")]
public sealed class EventSessionsController(IEntityService<EventSession> service) : EntityControllerBase<EventSession>(service) { }

[Route("api/v{version:apiVersion}/event-feedback")]
public sealed class EventFeedbackController(IEntityService<EventFeedback> service) : EntityControllerBase<EventFeedback>(service) { }

[Route("api/v{version:apiVersion}/roles")]
public sealed class RolesController(IEntityService<Role> service) : EntityControllerBase<Role>(service) { }
