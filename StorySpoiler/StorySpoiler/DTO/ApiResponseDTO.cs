using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace StorySpoiler.DTO
{
   public class ApiResponseDTO
   {
      [JsonPropertyName("msg")]
      public required string Msg { get; set; }

      [JsonPropertyName("storyId")]
      public string? StoryId { get; set; }
   }
}
