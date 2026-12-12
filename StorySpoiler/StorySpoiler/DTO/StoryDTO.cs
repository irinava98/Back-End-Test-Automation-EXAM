using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace StorySpoiler.DTO
{
   public class StoryDTO
   {
      [JsonPropertyName("title")]
      public required string Title { get; set; }

      [JsonPropertyName("description")]
      public required string Description { get; set; }

      [JsonPropertyName("url")]
      public string? Url { get; set; }
   }
}
