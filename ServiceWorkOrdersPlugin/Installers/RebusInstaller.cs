// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Castle.MicroKernel.Registration;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.Windsor;
using Rebus.Config;
using System;
using System.Collections.Generic;
using System.Text;
using Rebus.Logging;

namespace ServiceWorkOrdersPlugin.Installers
{
    public class RebusInstaller : IWindsorInstaller
    {
        private readonly string _connectionString;
        private readonly int _maxParallelism;
        private readonly int _numberOfWorkers;
        private readonly string _rabbitMqUser;
        private readonly string _rabbitMqPassword;
        private readonly string _rabbitMqHost;

        public RebusInstaller(string connectionString, int maxParallelism, int numberOfWorkers, string rabbitMqUser, string rabbitMqPassword, string rabbitMqHost)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentNullException(nameof(connectionString));
            }
            _connectionString = connectionString;
            _maxParallelism = maxParallelism;
            _numberOfWorkers = numberOfWorkers;
            _rabbitMqUser = rabbitMqUser;
            _rabbitMqPassword = rabbitMqPassword;
            _rabbitMqHost = rabbitMqHost;
        }

        public void Install(IWindsorContainer container, IConfigurationStore store)
        {
            Configure.With(new CastleWindsorContainerAdapter(container))
                .Logging(l => l.ColoredConsole(LogLevel.Info))
                .Transport(t => t.UseRabbitMq($"amqp://{_rabbitMqUser}:{_rabbitMqPassword}@{_rabbitMqHost}", "eform-service-workorders-plugin"))
                .Options(o =>
                {
                    o.SetMaxParallelism(_maxParallelism);
                    o.SetNumberOfWorkers(_numberOfWorkers);
                })
                .Start();
        }
    }
}
