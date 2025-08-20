using Common;
using MatchMaking.Domain;
using MatchMaking.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace MatchMaking.Service.Endpoints;

public static class MatchEndpoints
{
    public static IEndpointRouteBuilder MapMatchEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/matches").WithTags("Matches");

        group.MapPost("/search", SearchMatch);
        group.MapGet("/", GetMatch);

        return routes;
    }

    private static async Task<IResult> SearchMatch(
        [FromQuery] string userId,
        IMatchingService matchingService,
        CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Results.BadRequest("Invalid userId");

        var result = await matchingService.RequestMatchAsync(userId, token);

        return result.CurrentValue switch
        {
            Ok => Results.Created(),
            AlreadyExists => Results.Conflict(),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    private static IResult GetMatch(
        [FromQuery] string userId,
        IMatchingService matchingService)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Results.BadRequest("Invalid userId");

        var result = matchingService.AskForMatchCompleted(userId);

        return result.CurrentValue switch
        {
            CompletedMatchEntity cm => Results.Ok(CompletedMatchResponse.From(cm)),
            NotExists => Results.NotFound(),
            NotReady => Results.Accepted(),
            _ => throw new ArgumentOutOfRangeException(),
        };
    }
}

public record CompletedMatchResponse(string MatchId, IEnumerable<string> UserIds)
{
    public static CompletedMatchResponse From(CompletedMatchEntity completedMatchEntity)
    {
        return new CompletedMatchResponse(completedMatchEntity.MatchId, completedMatchEntity.UserIds.ToArray());
    }
}