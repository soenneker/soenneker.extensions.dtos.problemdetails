using System;
using System.Net;
using Soenneker.Dtos.ProblemDetails;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Dtos.ProblemDetails.Tests;

public sealed class ProblemDetailsDtosExtensionTests : UnitTest
{
    [Test]
    public void Null_problem_cannot_produce_a_successful_operation()
    {
        ProblemDetailsDto problem = null!;
        try
        {
            problem.ToOperationResult(HttpStatusCode.BadRequest);
        }
        catch (ArgumentNullException ex) when (ex.ParamName == "problem")
        {
            return;
        }

        throw new InvalidOperationException("Expected a missing problem to be rejected.");
    }

    [Test]
    public void Explicit_status_takes_precedence_over_problem_status()
    {
        var problem = new ProblemDetailsDto { Status = 404 };
        var result = problem.ToOperationResult(HttpStatusCode.Conflict);
        if (result.Succeeded || result.StatusCode != 409 || !ReferenceEquals(result.Problem, problem))
            throw new InvalidOperationException("Expected the original problem and the explicit status.");
    }
}
