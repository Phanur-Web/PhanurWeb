// 通用 HTTP 请求函数

async function getJson(url) {

    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(`HTTP ${response.status}`);
    }

    return await response.json();
}


// 通用 HTML 元素创建函数

function createElement(tag, text, className) {

    const element = document.createElement(tag);

    if (text != null) {
        element.textContent = text;
    }

    if (className) {
        element.className = className;
    }

    return element;
}


// 渲染领域列表

function renderDomains(categories) {

    const container =
        document.getElementById("domain-list");

    container.replaceChildren();

    const rootCategories = categories.filter(
        category => category.parentId === null
    );

    if (rootCategories.length === 0) {

        container.textContent = "暂无领域";
        return;

    }

    for (const category of rootCategories) {

        const card = createElement(
            "article", null, "domain-card"
        );

        const title = createElement(
            "h3", category.name
        );

        const description = createElement(
            "p", category.description
        );

        card.appendChild(title);
        card.appendChild(description);

        if (category.introductionSlug === null) {

            const note = createElement(
                "small", "导言筹备中"
            );

            card.appendChild(note);
        }

        container.appendChild(card);
    }
}


// 渲染文章列表

function renderPosts(posts, categories) {

    const container =
        document.getElementById("post-list");

    container.replaceChildren();

    const categoryMap = new Map(
        categories.map(
            category => [category.id, category.name]
        )
    );

    if (posts.length === 0) {

        container.textContent = "暂无已发布文章";
        return;

    }

    for (const post of posts) {

        const card = createElement(
            "article", null, "post-card"
        );

        const categoryName =
            categoryMap.get(post.categoryId)
            ?? "分类信息暂不可用";

        const date = new Date(
            post.publishedAt
        ).toLocaleDateString("zh-CN");

        const metadata = createElement(
            "p",
            `${categoryName} · ${date}`,
            "post-meta"
        );

        const title = createElement("h3");

        const link = createElement(
            "a", post.title
        );

        link.href =
            `/posts/${encodeURIComponent(post.slug)}/`;

        title.appendChild(link);

        const summary = createElement(
            "p", post.summary, "post-summary"
        );

        card.appendChild(metadata);
        card.appendChild(title);
        card.appendChild(summary);

        container.appendChild(card);
    }
}


// 首页初始化程序

async function initializeHome() {

    let categories = [];

    try {

        categories = await getJson(
            "/api/v1/categories"
        );

        renderDomains(categories);

    } catch (error) {

        document.getElementById(
            "domain-list"
        ).textContent = "领域加载失败";

        console.error(error);
    }

    try {

        const data = await getJson(
            "/api/v1/posts?page=1&pageSize=5"
        );

        renderPosts(data.items, categories);

    } catch (error) {

        document.getElementById(
            "post-list"
        ).textContent = "文章加载失败";

        console.error(error);
    }
}


initializeHome();