using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Aura.Desktop.Applications.Models;

namespace Aura.Desktop.Applications.Providers;

public interface IApplicationProvider
{
    Task<IReadOnlyList<InstalledApplication>> DiscoverAsync(
        CancellationToken cancellationToken = default);
}
