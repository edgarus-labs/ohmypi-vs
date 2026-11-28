using System.Collections.Generic;

namespace Omp.Core;

/// <summary>
/// Represents a base response structure for user interactions, providing factory methods to create responses based on values, confirmations, cancellations, or sets of answers.
/// </summary>
public abstract class InteractionResponse
{
    public static InteractionResponse FromValue(string value) => new ValueResponse { Value = value };

    public static InteractionResponse FromConfirmed(bool confirmed) => new ConfirmedResponse { Confirmed = confirmed };

    public static InteractionResponse Cancelled() => new CancelledResponse();

    public static InteractionResponse FromAnswers(IReadOnlyList<AskAnswer> answers) => new AnswersResponse { Answers = answers };
}
