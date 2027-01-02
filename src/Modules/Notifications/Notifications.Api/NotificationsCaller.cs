using System.Text.Json.Serialization;
using FabricPilot.BuildingBlocks.Identity;
using Microsoft.AspNetCore.Http;

namespace FabricPilot.Modules.Notifications.Api;

/// <summary>
/// Who calls: the person the access token names (<see cref="SubjectClaims.SubjectId"/>). An endpoint takes it as a
/// parameter and passes it to the request's mapping, which makes the module's own identifier of it. It binds nothing
/// where the token names no person, which the host answers with 400; the module's group refuses such a token before.
/// It is a parameter only, bare: never a member of a request, which a client fills.
/// </summary>
[JsonConverter(typeof(NotFromJson<NotificationsCaller>))]
public sealed record NotificationsCaller(Guid Person)
{
    public static ValueTask<NotificationsCaller?> BindAsync(HttpContext context)
    {
        Ensure.That(context).IsNotNull();

        var caller = context.User.SubjectId() is { } person
            ? new NotificationsCaller(person)
            : null;
        return ValueTask.FromResult(caller);
    }
}
