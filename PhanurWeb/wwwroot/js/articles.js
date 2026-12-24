async function getJson(url) {

    const response = await fetch(url);

    if (!response.ok) {
        const error = new Error(
            `HTTP ${response.status}`
        );

        error.status = response.status;

        throw error;
    }

    return await response.json();
}


function createElement(tag, text, className) {

    const element = document.createElement(tag);

    if (text !== undefined) {
        element.textContent = text;
    }

    if (className) {
        element.className = className;
    }

    return element;
}


function formatDate(value) {

    return new Date(value).toLocaleDateString(
        "zh-CN"
    );
}


function getPostUrl(slug) {

    return `/posts/${encodeURIComponent(slug)}/`;
}


function getListUrl(page) {

    return page === 1
        ? "/posts/"
        : `/posts/page/${page}/`;
}


function showStatus(message) {

    document.getElementById(
        "page-status"
    ).textContent = message;
}

async function renderPostList() {

    const parts = location.pathname
        .split("/")
        .filter(Boolean);

    const page = parts[1] === "page"
        ? Number(parts[2])
        : 1;

    const pageSize = 10;

    if (!Number.isSafeInteger(page) || page < 1) {
        showStatus("页码无效。");
        return;
    }

    const [result, categories] = await Promise.all([

        getJson(
            `/api/v1/posts?page=${page}&pageSize=${pageSize}`
        ),

        getJson("/api/v1/categories")

    ]);

    const categoryMap = new Map(

        categories.map(category => [
            category.id,
            category.name
        ])

    );

    const container =
        document.getElementById("post-list");

    container.replaceChildren();

    for (const post of result.items) {

        const card = createElement(
            "article", undefined, "post-card"
        );

        const title = createElement("h2");

        const link = createElement(
            "a", post.title
        );

        link.href = getPostUrl(post.slug);

        title.appendChild(link);

        const summary = createElement(
            "p", post.summary
        );

        const category =
            categoryMap.get(post.categoryId)
            ?? "未分类";

        const meta = createElement(
            "div",
            `${category} · ${formatDate(post.publishedAt)}`,
            "post-meta"
        );

        card.append(title, summary, meta);

        container.appendChild(card);
    }

    const pagination =
        document.getElementById("pagination");

    pagination.replaceChildren();

    if (result.items.length === 0) {

        showStatus(
            result.total === 0
                ? "暂无已发布文章。"
                : "这一页没有文章。"
        );

        if (page > 1) {
            const first = createElement(
                "a", "返回第一页"
            );

            first.href = "/posts/";

            pagination.appendChild(first);
        }

        return;
    }

    showStatus(`共 ${result.total} 篇文章`);

    if (page > 1) {

        const previous =
            createElement("a", "上一页");

        previous.href = getListUrl(page - 1);

        pagination.appendChild(previous);
    }

    if (page * pageSize < result.total) {

        const next =
            createElement("a", "下一页");

        next.href = getListUrl(page + 1);

        pagination.appendChild(next);
    }
}

async function renderPostDetail() {

    const parts = location.pathname
        .split("/")
        .filter(Boolean);

    const slug = decodeURIComponent(
        parts[1] ?? ""
    );

    if (!slug) {
        showStatus("未指定文章。");
        return;
    }

    const [post, categories] = await Promise.all([

        getJson(
            `/api/v1/posts/by-slug/${encodeURIComponent(slug)}`
        ),

        getJson("/api/v1/categories")

    ]);

    const category = categories.find(
        item => item.id === post.categoryId
    );

    document.title =
        `${post.title} - PhanurWeb`;

    document.getElementById(
        "post-title"
    ).textContent = post.title;

    document.getElementById(
        "post-summary"
    ).textContent = post.summary;

    document.getElementById(
        "post-meta"
    ).textContent =
        `${category?.name ?? "未分类"} · ` +
        formatDate(post.publishedAt);

    // 将 Markdown 转换成 HTML

    const rawHtml = marked.parse(post.content);

    // 对 HTML 进行安全过滤

    const safeHtml = DOMPurify.sanitize(
        rawHtml,
        {
            USE_PROFILES: { html: true },
            FORBID_TAGS: ["style", "form"],
            FORBID_ATTR: ["style"]
        }
    );

    document.getElementById(
        "post-content"
    ).innerHTML = safeHtml;

    buildTableOfContents();

    document.getElementById(
        "post-detail"
    ).hidden = false;

    showStatus("");
}

function buildTableOfContents() {

    const content =
        document.getElementById("post-content");

    const toc =
        document.getElementById("post-toc");

    toc.replaceChildren();

    const headings =
        content.querySelectorAll("h2, h3");

    if (headings.length < 3) {
        toc.hidden = true;
        return;
    }

    toc.appendChild(
        createElement("h2", "文章目录")
    );

    const list = createElement("ul");

    headings.forEach((heading, index) => {

        heading.id = `section-${index + 1}`;

        const item = createElement("li");

        const link = createElement(
            "a", heading.textContent
        );

        link.href = `#${heading.id}`;

        if (heading.tagName === "H3") {
            item.className = "toc-subheading";
        }

        item.appendChild(link);

        list.appendChild(item);
    });

    toc.appendChild(list);

    toc.hidden = false;
}

async function initializePage() {

    const page = document.body.dataset.page;

    try {

        if (page === "posts") {

            await renderPostList();

        } else if (page === "post") {

            await renderPostDetail();

        }

    } catch (error) {

        console.error(error);

        if (error.status === 404) {

            showStatus(
                "文章不存在或尚未发布。"
            );

        } else {

            showStatus(
                "内容加载失败，请稍后重试。"
            );

        }
    }
}


document.addEventListener(
    "DOMContentLoaded",
    initializePage
);