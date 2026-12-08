using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ECommerce.Application.Common
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProductSortingOptions
    {
        None,
        NameAsc,
        NameDesc,
        PriceAsc,
        PriceDesc
    }
}
