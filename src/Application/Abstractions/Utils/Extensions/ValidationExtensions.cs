using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Utils.Extensions;

public static class ValidationExtensions
{
    public static IRuleBuilderOptions<T, TProperty> WithError<T, TProperty>(
        this IRuleBuilderOptions<T, TProperty> rule, Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return rule.WithMessage(error.Description).WithErrorCode(error.Code);
    }
}
