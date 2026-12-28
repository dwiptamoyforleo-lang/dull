const form = document.getElementById("password-form");
const input = document.getElementById("password");
const message = document.getElementById("message");

// Only the SHA-256 digest is stored here, not the original password.
const expectedDigest = "c53707bcf4874ae28b4b4b89f60e91cf104f2c9da948ddcbac8b654a0b035845";

async function sha256(value) {
  const bytes = new TextEncoder().encode(value);
  const digest = await crypto.subtle.digest("SHA-256", bytes);
  return Array.from(new Uint8Array(digest), byte => byte.toString(16).padStart(2, "0")).join("");
}

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  message.textContent = "";
  const submittedDigest = await sha256(input.value);
  if (submittedDigest === expectedDigest) {
    message.textContent = "ACCESS CONFIRMED";
  } else {
    message.textContent = "INCORRECT PASSWORD";
    input.select();
  }
});