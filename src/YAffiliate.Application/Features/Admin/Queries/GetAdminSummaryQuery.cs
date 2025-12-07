using MediatR;
using YAffiliate.Application.Features.Admin.Dtos;

namespace YAffiliate.Application.Features.Admin.Queries;

public class GetAdminSummaryQuery : IRequest<DashboardSummary>
{
}
