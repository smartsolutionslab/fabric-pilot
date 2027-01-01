using FabricPilot.Contracts.Identity;

namespace FabricPilot.Modules.Identity.Application.DTOs;

public static class StaffMemberMappings
{
    extension(StaffMember member)
    {
        public StaffMemberDto ToDto()
        {
            Ensure.That(member).IsNotNull();
            return new StaffMemberDto(member.UserName, member.FirstName, member.LastName);
        }
    }
}
