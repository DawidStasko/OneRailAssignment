using SharedUtilities.CustomValidationAttributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DataContracts.ProductsService;

public record struct PostProductRequest(
    [NotNullOrWhiteSpace(ErrorMessage = "Name must be set and cannot be emty or whitespace only.")] string Name,
    [Required, Range(typeof(Decimal), "0M", "79228162514264337593543950335M",
    ErrorMessage = "Price must be greater than 0." , MinimumIsExclusive = true)] decimal Price,
    string? Description,
    [Range(0, int.MaxValue, ErrorMessage = "Amount if set can not be negative.")] int Amount = 0);