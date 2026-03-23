using System;
using System.Collections.Generic;
using System.Text;

namespace DataContracts.ProductsService;

public record ProductResponse(Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Amount,
    DateTime CreatedAt,
    DateTime UpdatedAt);