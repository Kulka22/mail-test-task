const form = document.querySelector("#copy-form");
const toField = document.querySelector("#to");
const copyField = document.querySelector("#copy");
const resultTo = document.querySelector("#result-to");
const resultCopy = document.querySelector("#result-copy");
const submitButton = document.querySelector("#submit");
const errorMessage = document.querySelector("#error");

form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const email = { To: toField.value, Copy: copyField.value };
    submitButton.disabled = true;
    resultTo.value = "";
    resultCopy.value = "";
    errorMessage.hidden = true;

    try {
        const response = await fetch("/emails/apply-copy-rules", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(email)
        });

        if (!response.ok) {
            const problem = await response.json().catch(() => null);
            showError(problem?.detail ?? "Не удалось обработать письмо.");
            return;
        }

        const result = await response.json();
        resultTo.value = result.To;
        resultCopy.value = result.Copy;
    } catch {
        showError("Не удалось получить ответ от сервиса.");
    } finally {
        submitButton.disabled = false;
    }
});

function showError(message) {
    errorMessage.textContent = message;
    errorMessage.hidden = false;
}
