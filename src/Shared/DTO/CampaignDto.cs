using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTO;

public record CampaignDto(Guid Id, string Name, string? Description);

public record CharacterDto(Guid Id, string Name);

public record NoteDto(Guid Id, string Title, string Content);

