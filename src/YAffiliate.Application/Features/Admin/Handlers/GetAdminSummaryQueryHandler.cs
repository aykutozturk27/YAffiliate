using MediatR;
using Microsoft.EntityFrameworkCore;
using YAffiliate.Application.Abstractions.Persistence;
using YAffiliate.Application.Features.Admin.Dtos;
using YAffiliate.Application.Features.Admin.Queries;
using YAffiliate.Domain.Concrete.Users;
using YAffiliate.Domain.Constants;

namespace YAffiliate.Application.Features.Admin.Handlers;

public class GetAdminSummaryQueryHandler
: IRequestHandler<GetAdminSummaryQuery, DashboardSummary>
{
    private readonly IRepository<User> _userRepository;

    public GetAdminSummaryQueryHandler(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<DashboardSummary> Handle(GetAdminSummaryQuery request, CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetListAsync(null, ct: cancellationToken);

        var summary = new DashboardSummary
        {
            CustomerCount = users.Count(u => u.RoleName == RoleNames.Customer.ToString()),
            ManagerCount = users.Count(u => u.RoleName == RoleNames.Manager.ToString()),
            AdminCount = users.Count(u => u.RoleName == RoleNames.Admin.ToString())
        };

        return summary;
    }
}
