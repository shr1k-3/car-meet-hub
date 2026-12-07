// CarMeetHub – AJAX comments for the meet details page.
// Talks to the REST API in CommentsController (api/comments).
// SECURITY: user text is always inserted with textContent (never innerHTML) => no XSS.
(function () {
    'use strict';

    const section = document.getElementById('comments');
    if (!section) {
        return;
    }

    const meetId = Number(section.dataset.meetId);
    const apiUrl = section.dataset.apiUrl;
    const csrfToken = section.dataset.csrfToken;

    const list = document.getElementById('comments-list');
    const counter = document.getElementById('comments-count');
    const form = document.getElementById('comment-form');
    const textarea = document.getElementById('comment-content');
    const charCounter = document.getElementById('comment-chars');
    const errorBox = document.getElementById('comment-error');

    function formatDate(isoString) {
        // The server stores UTC values; add "Z" when the time zone is missing
        const normalized = /Z|[+-]\d{2}:\d{2}$/.test(isoString) ? isoString : isoString + 'Z';
        return new Date(normalized).toLocaleString('bg-BG', {
            day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit'
        });
    }

    function createCommentElement(comment) {
        const wrapper = document.createElement('article');
        wrapper.className = 'comment';
        wrapper.dataset.commentId = comment.id;

        const header = document.createElement('div');
        header.className = 'd-flex justify-content-between align-items-center gap-2';

        const meta = document.createElement('div');
        meta.className = 'small';

        const author = document.createElement('strong');
        author.textContent = comment.authorName;

        const date = document.createElement('span');
        date.className = 'text-secondary ms-2';
        date.textContent = formatDate(comment.createdOn);

        meta.append(author, date);
        header.appendChild(meta);

        if (comment.canDelete) {
            const deleteButton = document.createElement('button');
            deleteButton.type = 'button';
            deleteButton.className = 'btn btn-link btn-sm text-danger p-0';
            deleteButton.title = 'Изтрий';
            deleteButton.innerHTML = '<i class="bi bi-trash"></i>'; // static markup only
            deleteButton.addEventListener('click', function () {
                deleteComment(comment.id, wrapper);
            });
            header.appendChild(deleteButton);
        }

        const content = document.createElement('p');
        content.className = 'comment-content';
        content.textContent = comment.content;

        wrapper.append(header, content);
        return wrapper;
    }

    function showEmptyState() {
        if (list.querySelector('.comment')) {
            return;
        }

        const empty = document.createElement('p');
        empty.className = 'text-secondary small mb-0 comments-empty';
        empty.textContent = 'Все още няма коментари. Бъдете първи!';
        list.appendChild(empty);
    }

    function updateCounter() {
        counter.textContent = list.querySelectorAll('.comment').length;
    }

    async function readError(response) {
        try {
            const data = await response.json();
            if (data.error) {
                return data.error;
            }
            if (data.errors) {
                return Object.values(data.errors).flat().join(' ');
            }
        } catch (e) {
            // ignore – not JSON
        }
        return 'Възникна грешка (' + response.status + ').';
    }

    async function loadComments() {
        try {
            const response = await fetch(apiUrl + '?meetId=' + encodeURIComponent(meetId), {
                headers: { 'Accept': 'application/json' },
                credentials: 'same-origin'
            });

            list.replaceChildren();

            if (!response.ok) {
                const error = document.createElement('p');
                error.className = 'text-danger small';
                error.textContent = await readError(response);
                list.appendChild(error);
                return;
            }

            const comments = await response.json();
            comments.forEach(function (comment) {
                list.appendChild(createCommentElement(comment));
            });

            showEmptyState();
            updateCounter();
        } catch (e) {
            list.replaceChildren();
            const error = document.createElement('p');
            error.className = 'text-danger small';
            error.textContent = 'Коментарите не могат да бъдат заредени.';
            list.appendChild(error);
        }
    }

    async function addComment(content) {
        const response = await fetch(apiUrl, {
            method: 'POST',
            credentials: 'same-origin',
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json',
                'X-CSRF-TOKEN': csrfToken
            },
            body: JSON.stringify({ meetId: meetId, content: content })
        });

        if (!response.ok) {
            throw new Error(await readError(response));
        }

        return response.json();
    }

    async function deleteComment(id, element) {
        if (!window.confirm('Да се изтрие ли коментарът?')) {
            return;
        }

        const response = await fetch(apiUrl + '/' + encodeURIComponent(id), {
            method: 'DELETE',
            credentials: 'same-origin',
            headers: { 'X-CSRF-TOKEN': csrfToken }
        });

        if (response.ok) {
            element.remove();
            showEmptyState();
            updateCounter();
        } else {
            window.alert(await readError(response));
        }
    }

    if (form) {
        textarea.addEventListener('input', function () {
            charCounter.textContent = textarea.value.length;
        });

        form.addEventListener('submit', async function (event) {
            event.preventDefault();
            errorBox.textContent = '';

            const content = textarea.value.trim();
            if (content.length < 2) {
                errorBox.textContent = 'Коментарът трябва да е поне 2 символа.';
                return;
            }

            const submitButton = form.querySelector('button[type="submit"]');
            submitButton.disabled = true;

            try {
                const comment = await addComment(content);
                const empty = list.querySelector('.comments-empty');
                if (empty) {
                    empty.remove();
                }

                list.appendChild(createCommentElement(comment));
                updateCounter();

                textarea.value = '';
                charCounter.textContent = '0';
            } catch (e) {
                errorBox.textContent = e.message;
            } finally {
                submitButton.disabled = false;
            }
        });
    }

    loadComments();
})();
