global using System.Diagnostics;
global using System.Reflection;
global using System.Text;
global using System.Threading.RateLimiting;

global using AMS.API.Common;
global using AMS.API.Common.Behaviours;
global using AMS.API.Common.CResults;
global using AMS.API.Common.Interfaces;
global using AMS.API.Common.OpenApi.Transformers;
global using AMS.API.Data;
global using AMS.API.Data.Interceptors;
global using AMS.API.Data.Models;

global using Asp.Versioning;

global using FluentValidation;

global using MediatR;

global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.RateLimiting;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Diagnostics;
global using Microsoft.Extensions.Caching.Hybrid;

global using Shared.Contracts;
global using Shared.Requests;
global using Shared.Responses;