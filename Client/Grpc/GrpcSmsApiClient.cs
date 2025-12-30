using Client.Abstractions;
using Client.Configurations;
using Domain.Models;
using Domain.Results;
using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using Microsoft.Extensions.Options;
using GrpcClient = Sms.Test.SmsTestService.SmsTestServiceClient;
using GrpcGetMenuResponse = Sms.Test.GetMenuResponse;
using GrpcMenuItem = Sms.Test.MenuItem;
using GrpcOrder = Sms.Test.Order;
using GrpcOrderItem = Sms.Test.OrderItem;
using GrpcSendOrderResponse = Sms.Test.SendOrderResponse;

namespace Client.Grpc
{
    public class GrpcSmsApiClient : ISmsApiClient
    {
        private readonly SmsApiOptions _options;

        public GrpcSmsApiClient(IOptions<SmsApiOptions> options)
        {
            _options = options.Value;

            if (string.IsNullOrWhiteSpace(_options.GrpcAddress))
                throw new InvalidOperationException("SmsApiOptions.GrpcAddress is not configured.");
        }

        private GrpcClient CreateClient()
        {
            var channel = GrpcChannel.ForAddress(_options.GrpcAddress);
            return new GrpcClient(channel);
        }

        public async Task<GetMenuResult> GetMenuAsync(
            bool withPrice,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var client = CreateClient();

                var response = await client.GetMenuAsync(
                    new BoolValue { Value = withPrice },
                    cancellationToken: cancellationToken);

                if (!response.Success)
                {
                    return new GetMenuResult
                    {
                        Success = false,
                        ErrorMessage = response.ErrorMessage
                    };
                }

                var items = response.MenuItems
                    .Select(MapMenuItemFromGrpc)
                    .ToList();

                return new GetMenuResult
                {
                    Success = true,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                return new GetMenuResult
                {
                    Success = false,
                    ErrorMessage = $"gRPC error: {ex.Message}"
                };
            }
        }

        public async Task<SendOrderResult> SendOrderAsync(
            Order order,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var client = CreateClient();

                var grpcOrder = new GrpcOrder
                {
                    Id = order.Id.ToString()
                };

                grpcOrder.OrderItems.AddRange(
                    order.Items.Select(i => new GrpcOrderItem
                    {
                        Id = i.Id,
                        Quantity = (double)i.Quantity
                    }));

                var response = await client.SendOrderAsync(
                    grpcOrder,
                    cancellationToken: cancellationToken);

                if (!response.Success)
                {
                    return new SendOrderResult
                    {
                        Success = false,
                        ErrorMessage = response.ErrorMessage
                    };
                }

                return new SendOrderResult { Success = true };
            }
            catch (Exception ex)
            {
                return new SendOrderResult
                {
                    Success = false,
                    ErrorMessage = $"gRPC error: {ex.Message}"
                };
            }
        }
        

        private static MenuItem MapMenuItemFromGrpc(GrpcMenuItem m) =>
            new()
            {
                Id = m.Id,
                Article = m.Article,
                Name = m.Name,
                Price = (decimal)m.Price,
                IsWeighted = m.IsWeighted,
                FullPath = m.FullPath,
                Barcodes = m.Barcodes.ToList()
            };
    }
}
