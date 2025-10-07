document.addEventListener('DOMContentLoaded', () => {
    // === CORREÇÃO: Usando a porta HTTP 5247 conforme o terminal ===
    const apiUrl = 'http://localhost:5247/api/Video'; 

    const inputId = document.getElementById('youtubeId');
    const submitButton = document.getElementById('submitButton');
    const resultDiv = document.getElementById('result');
    const messageP = document.getElementById('message');
    const detailsDiv = document.getElementById('video-details');
    const loadingDiv = document.getElementById('loading');

    // Função auxiliar para mostrar/esconder elementos
    const toggleDisplay = (element, show) => {
        element.classList.toggle('hidden', !show);
    };

    const handleSubmit = async () => {
        const youtubeId = inputId.value.trim();
        
        if (!youtubeId) {
            alert("Por favor, insira um ID de vídeo válido.");
            return;
        }

        // 1. Mostrar estado de carregamento
        toggleDisplay(resultDiv, false);
        toggleDisplay(loadingDiv, true);
        messageP.textContent = '';
        detailsDiv.innerHTML = '';
        submitButton.disabled = true;

        const requestBody = JSON.stringify({ youtubeId: youtubeId });

        try {
            // 2. Enviar requisição POST para a sua API
            const response = await fetch(apiUrl, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: requestBody
            });

            const data = await response.json();

            // 3. Processar a resposta
            if (response.ok) {
                // Sucesso (201 Created)
                messageP.textContent = `SUCESSO! Vídeo salvo no banco de dados. (ID Interno: ${data.id})`;
                messageP.style.color = 'green';
                
                // Exibir detalhes
                detailsDiv.innerHTML = `
                    <p><strong>Título:</strong> ${data.title}</p>
                    <p><strong>Canal:</strong> ${data.channelTitle}</p>
                    <p><strong>Publicação:</strong> ${new Date(data.publishedAt).toLocaleDateString()}</p>
                    <img src="${data.thumbnailUrl}" alt="Thumbnail" style="max-width: 100%;">
                    <a href="${data.url}" target="_blank">Ver no YouTube</a>
                `;
            } else {
                // Falha (400, 404, 500)
                const errorMessage = data.message || `Erro do Servidor. Verifique o Swagger para mais detalhes.`;
                messageP.textContent = `FALHA (Status: ${response.status}): ${errorMessage}`;
                messageP.style.color = 'red';
                detailsDiv.innerHTML = '';
            }

        } catch (error) {
            // Este catch pega erros de rede, como URL incorreta ou servidor offline
            messageP.textContent = `Erro de Conexão: O servidor não respondeu. Verifique se o Backend está rodando no endereço correto (${apiUrl}).`;
            messageP.style.color = 'red';
        } finally {
            // 4. Finalizar
            toggleDisplay(loadingDiv, false);
            toggleDisplay(resultDiv, true);
            submitButton.disabled = false;
        }
    };

    submitButton.addEventListener('click', handleSubmit);
});
