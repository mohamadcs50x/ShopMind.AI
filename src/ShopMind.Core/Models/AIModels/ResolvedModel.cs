using Microsoft.Extensions.AI;
using ShopMind.Core.Entities;

namespace ShopMind.Core.Models.AIModels;

public sealed record ResolvedModel(IChatClient Adapter, AIModel Profile);