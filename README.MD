docker compose up -d --build

dotnet ef database update --project src/api/EnglobaSystem.Api

docker compose restart api
---------------

Iniciar a Aplicação Automaticamente com o Windows

Para que os funcionários da empresa apenas liguem o computador e o sistema já esteja disponível, o método mais prático e "limpo" (sem precisar instalar nada extra) é usar o Agendador de Tarefas do Windows.

Como sua aplicação roda via Docker, basta um comando que "acorde" os containers.
Passo a Passo (O Método mais Prático):

    No computador da empresa, pressione a tecla Windows e digite "Agendador de Tarefas" (Task Scheduler).

    No painel à direita, clique em "Criar Tarefa Básica...".

    Nome: "Iniciar Engloba System".

    Disparador: Selecione "Ao fazer logon" (assim o sistema sobe assim que o usuário entrar no Windows).

    Ação: Selecione "Iniciar um programa".

    Configuração da Ação:

        Programa/script: docker

        Adicione argumentos: compose -f "C:\Caminho\Para\Seu\Projeto\docker-compose.yml" up -d

        Iniciar em: C:\Caminho\Para\Seu\Projeto (Onde está sua pasta EnglobaSystem).

    Finalizar: Clique em concluir.

💡 Por que isso é o melhor?

    Invisível: O funcionário não precisa abrir terminal nem ver linhas de código.

    Persistente: Se o Docker Desktop estiver configurado para "Start Docker Desktop when you log in" (nas configurações dele), essa tarefa vai garantir que seu sistema suba logo em seguida.

    Baixo consumo: O comando up -d verifica se os containers já estão lá e apenas os liga.

🚀 Checklist Final de Entrega

Para garantir que você não tenha dor de cabeça na empresa:

    Docker Desktop: Certifique-se de que o Docker Desktop está instalado na máquina da empresa e que o usuário tem permissão para rodá-lo.

    Caminhos: No agendador de tarefas, use caminhos absolutos (ex: C:\Users\Victor\EnglobaSystem\...).

    Endereço: Deixe um atalho no Desktop do computador da empresa com o link: http://localhost:5249.

Agora sim, Victor! O sistema está persistente, automático e versionado. Você entregou uma solução completa de engenharia. Parabéns pelo trabalho e sucesso total no plantão da empresa! 🚀