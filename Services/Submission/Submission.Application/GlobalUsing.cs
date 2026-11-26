// Third-party
global using MediatR;
global using FluentValidation;
global using System.Text.Json.Serialization;

//internal
global using Blocks.MediatR;
global using Blocks.Domain;
global using Articles.Abstractions;
global using Articles.Abstractions.Enums;

//Domain
global using Submission.Domain.Entities;
global using Submission.Domain.Enums;

//Application
global using Submission.Application.Features.Shared;

//Presistance
global using Submission.Persistence.Repositories;
global using FileStorage.Contracts;

global using Blocks.EntityFramework;
global using Microsoft.EntityFrameworkCore;
global using Submission.Persistence;

global using AssetTypeDefinitionRepository = Blocks.EntityFramework.CachedRepository<
        Submission.Persistence.SubmissionDbContext,
        Submission.Domain.Entities.AssetTypeDefinition,
        Articles.Abstractions.Enums.AssetType>;