ARG DOTNET_VERSION=10.0
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION}

ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1

# The Ubuntu-based SDK image already has user "ubuntu" (UID/GID 1000)
USER ubuntu
WORKDIR /src

# Do the CLI first-run setup once, otherwise every --rm container warns about workloads
RUN dotnet workload list > /dev/null 2>&1