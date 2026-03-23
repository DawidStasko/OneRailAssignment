using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DataContracts.InventoryService;

public record PostInventoryRequest(
    [Required] Guid ProductId,
    [Required, Range(1, int.MaxValue, ErrorMessage = "Quatity must be greater than 0.")] int Quantity);