#!/usr/bin/env bash
set -euo pipefail

SOLUTION_NAME="NPS REQUISAÇÃO DE EXCLUSÃO.slnx"
TEMP_SOLUTION="temp_solution_for_creation.sln"

echo "Aplicando solução: $SOLUTION_NAME"

# Se já existir a solução com o nome desejado, faz backup
if [ -f "$SOLUTION_NAME" ]; then
  echo "Solução $SOLUTION_NAME já existe — criando backup ${SOLUTION_NAME}.bak"
  mv -f "$SOLUTION_NAME" "${SOLUTION_NAME}.bak"
fi

# Se já existir um .sln genérico (NpsExclusionApp.sln) usamos ele; se não, criamos um temporário e renomeamos
if [ -f "NpsExclusionApp.sln" ]; then
  echo "Renomeando NpsExclusionApp.sln -> $SOLUTION_NAME"
  mv -f "NpsExclusionApp.sln" "$SOLUTION_NAME"
else
  echo "Criando nova solução temporária e renomeando para $SOLUTION_NAME"
  dotnet new sln -n temp_solution_for_creation
  mv -f "${TEMP_SOLUTION}" "$SOLUTION_NAME"
fi

# Adiciona projetos se existirem (ignora erros se já adicionados)
echo "Adicionando projetos ao solution..."
dotnet sln "$SOLUTION_NAME" add "src/Shared/Shared.csproj" || true
dotnet sln "$SOLUTION_NAME" add "src/Api/Api.csproj" || true
dotnet sln "$SOLUTION_NAME" add "src/Client/Client.csproj" || true

echo "Restauração de pacotes..."
dotnet restore

echo
echo "Solução aplicada: $SOLUTION_NAME"
echo "Abra no Visual Studio 2026 via __File > Open > Project/Solution__ e selecione: $SOLUTION_NAME"
echo
echo "PASSOS RECOMENDADOS APÓS ABRIR:"
echo "1) Atualize src/Api/local.settings.json com SUPABASE_* e ConnectionStrings__Postgres."
echo "2) Execute migrations (ex.: dotnet ef migrations add Init -p src/Api -s src/Api)."
echo "3) Teste localmente (func start) ou Debug no Visual Studio."