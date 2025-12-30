using Domain.Models;
using Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Abstractions
{
    public interface ISmsApiClient
    {
        Task<GetMenuResult> GetMenuAsync(
            bool withPrice,
            CancellationToken cancellationToken = default);

        Task<SendOrderResult> SendOrderAsync(
            Order order,
            CancellationToken cancellationToken = default);
    }
}
