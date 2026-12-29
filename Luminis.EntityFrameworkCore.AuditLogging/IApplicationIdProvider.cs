using System;

namespace Luminis.EntityFrameworkCore.AuditLogging;

/// <summary>
/// Provides the application identifier for audit records.
/// </summary>
public interface IApplicationIdProvider
{
    /// <summary>
    /// Gets the application identifier.
    /// </summary>
    /// <returns>The application identifier.</returns>
    Guid GetApplicationId();
}
